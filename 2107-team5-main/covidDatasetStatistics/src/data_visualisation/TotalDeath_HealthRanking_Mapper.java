/*
 * Done by: Yvette
 */
package data_visualisation;

import java.io.*;
import java.util.Arrays;

import org.apache.hadoop.io.Text;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.LongWritable; 
import org.apache.hadoop.mapreduce.Mapper; 
  
public class TotalDeath_HealthRanking_Mapper extends Mapper<Object, Text, Text, Text>{
		private Text countryNameText = new Text();
		private Text totaldeath_divide_totalcase_healthcare_Text = new Text();
		//private Text HealthCareRanking_Text = new Text();
		
	    @Override
	    public void map(Object key, Text value, Context context) throws IOException, InterruptedException {
	    	String data = value.toString();
	    	String[] field = data.split("\t", -1);
	    	int[] totaldeath = new int[54]; // field[7]
	    	int[] totalCase = new int[54]; // field[8]
	    	int[] healthcareRanking = new int[54]; // field[4]
	    	String[] countryName = new String[54]; // field[1]
	    	//String totaldeath_totalCase_healthcareRanking_AsString = "";
	    	
	    	int forLoopCounter = 0;
	    	for (String eachLine: field) {
	    		if (null != field && field[7].length() > 0 && field[8].length() > 0 && field[4].length() > 0) {
	    			totaldeath[forLoopCounter] =  Integer.parseInt(field[7]);
		    		totalCase[forLoopCounter] = Integer.parseInt(field[8]);
		    		healthcareRanking[forLoopCounter] = Integer.parseInt(field[4]);
		    		countryName[forLoopCounter] = field[1];
		    		countryNameText.set(countryName[forLoopCounter]);
		    		float totaldeathcount = (totaldeath[forLoopCounter]/10000.0f);
		    		float totalCasecount = (totalCase[forLoopCounter]/10000.0f);
		    		float totalDeath_divide_totalCase_ratio = ((totaldeath[forLoopCounter]*100.0f) / totalCase[forLoopCounter]);
		    		//System.out.println("test" + totalDeath_divide_totalCase_ratio);		    		
		    		totaldeath_divide_totalcase_healthcare_Text.set(totalDeath_divide_totalCase_ratio + "_" + totaldeathcount + "_" + totalCasecount+ "_" + healthcareRanking[forLoopCounter]);
		    		context.write(countryNameText, totaldeath_divide_totalcase_healthcare_Text);
		    	}
	    	}	    	
	    }
	}