/*
 * Done by: Reynard Lim
 */
package data_visualisation;

import java.io.*;
import java.util.Arrays;

import org.apache.hadoop.io.Text;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.LongWritable; 
import org.apache.hadoop.mapreduce.Mapper; 
  
public class Recovered_vs_totalCases_Mapper extends Mapper<Object, Text, Text, Text>{
		private Text countryNameText = new Text();

		private Text recovered_vs_totalcases_Text = new Text();
		
	    @Override
	    public void map(Object key, Text value, Context context) throws IOException, InterruptedException {
	    	String data = value.toString();
	    	String[] field = data.split("\t", -1);
	    	int[] totalCase = new int[54]; //Total Cases
	    	String[] countryName = new String[54]; //Country Name
	    	int[] totalRecovered = new int[54]; // Recovered Field
	    	int[] ranking = new int[54]; // Health ranking
	    	// String recovered_vs_totalcases_AsString = "";
	    	int forLoopCounter = 0;
	    	for (String eachLine: field) {
	    		if (null != field && field[8].length() > 0 && field[6].length() > 0 && field[4].length() > 0) {
	    			// Initializing // 
		    		totalCase[forLoopCounter] = Integer.parseInt(field[8]); 
		    		totalRecovered[forLoopCounter] = Integer.parseInt(field[6]);
		    		ranking[forLoopCounter] = Integer.parseInt(field[4]);
		    		countryName[forLoopCounter] = field[1];
		    		/////////////////
		    		countryNameText.set(countryName[forLoopCounter]);
		    		float recovered_vs_totalcases = (float) (totalRecovered[forLoopCounter]*100.0 / totalCase[forLoopCounter]);
		  
		    	
		    		recovered_vs_totalcases_Text.set(ranking[forLoopCounter] + "_" + recovered_vs_totalcases + "_" + totalRecovered[forLoopCounter] + "_" + totalCase[forLoopCounter]);
/*		    		System.out.println("name = " + countryNameText.toString());
		    		System.out.println("analysis = " + recovered_vs_totalcases_Text.toString());*/
		    		context.write(countryNameText, recovered_vs_totalcases_Text);
		    	}
	    	}
	    }
	}