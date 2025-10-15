/*
 * Done by: Zac Tan
 */
package data_visualisation;

import java.io.*;
import java.util.Arrays;

import org.apache.hadoop.io.Text;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.LongWritable; 
import org.apache.hadoop.mapreduce.Mapper; 
  
public class average_vaccination_ratio_new_cases_Mapper extends Mapper<Object, Text, Text, Text>{
		private Text countryNameText = new Text();
		private Text average_vaccination_ratio_new_cases_Text = new Text();
		
	    @SuppressWarnings("unused")
		@Override
	    public void map(Object key, Text value, Context context) throws IOException, InterruptedException {
	    	String data = value.toString();
	    	String[] field = data.split("\t", -1);
	    	// country name -> field[1]
	    	// vaccinations per million in past 14 days -> field[11]
	    	// new cases in the past 14 days -> field[9]
	    	// population -> field[5]
	    	int[] vacPast14 = new int[54];
	    	int[] newCase14 = new int[54];
	    	int[] population = new int [54];
	    	String[] countryName = new String[54]; // field[1] 
	    	int forLoopCounter = 0;
	    	for (String eachLine: field) {
	    		if (null != field && field[9].length() > 0 && field[11].length() > 0 && field[5].length()>0) {
		    		vacPast14[forLoopCounter] =  Integer.parseInt(field[11]);
		    		newCase14[forLoopCounter] = Integer.parseInt(field[9]);
		    		population[forLoopCounter] = Integer.parseInt(field[5]);
		    		countryName[forLoopCounter] = field[1];
		    		countryNameText.set(countryName[forLoopCounter]);
		    		float newcase_divide_vaccination_ratio = (newCase14[forLoopCounter] * 100.0f / vacPast14[forLoopCounter] /1000000.0f * population[forLoopCounter]);
		    		average_vaccination_ratio_new_cases_Text.set(newcase_divide_vaccination_ratio + "_" + newCase14[forLoopCounter] + "_" + vacPast14[forLoopCounter]);
		    		context.write(countryNameText, average_vaccination_ratio_new_cases_Text);
		    	}
	    	}
	    }
	}
