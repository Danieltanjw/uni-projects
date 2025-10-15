/*
 * Done by: Cheng Zhi Wen
 */
package data_visualisation;


import java.io.*;
import java.util.Arrays;

import org.apache.hadoop.io.Text;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.LongWritable; 
import org.apache.hadoop.mapreduce.Mapper; 
  
public class TotalCase_popDensity_ratio_Mapper extends Mapper<Object, Text, Text, Text>{
		private Text countryNameText = new Text();
		//private DoubleWritable totalCase_divide_popDensity = new DoubleWritable(0);	
		private Text totalCase_divide_popDensity_Text = new Text();
		
	    @Override
	    public void map(Object key, Text value, Context context) throws IOException, InterruptedException {
	    	String data = value.toString();
	    	String[] field = data.split("\t", -1);
	    	double[] popDensity = new double[54]; // field[2]
	    	int[] totalCase = new int[54]; //field[8]
	    	String[] countryName = new String[54]; //field[1]
	    	String countryName_totalCase_popDensity_AsString = "";
	    	int forLoopCounter = 0;
	    	for (String eachLine: field) {
	    		if (null != field && field[2].length() > 0 && field[8].length() > 0) {
		    		popDensity[forLoopCounter] =  Double.parseDouble(field[2]);
		    		totalCase[forLoopCounter] = Integer.parseInt(field[8]);
		    		countryName[forLoopCounter] = field[1];
		    		countryNameText.set(countryName[forLoopCounter]);
		    		double totalCase_divide_popDensity_ratio = totalCase[forLoopCounter] / popDensity[forLoopCounter];
//		    		totalCase_divide_popDensity.set(totalCase_divide_popDensity_ratio);
		    		totalCase_divide_popDensity_Text.set(totalCase_divide_popDensity_ratio + "_" + totalCase[forLoopCounter] + "_" + popDensity[forLoopCounter]);
		    		context.write(countryNameText, totalCase_divide_popDensity_Text);
		    	}
	    	}
	    	
	    	
	    	/*String[] parts = value.toString().split("\t");
	        String country;
	        String fatalitiesPerCase;
	        if (parts[2] != null && parts[1] != null) {
	            country = parts[1];
	            fatalitiesPerCase = parts[2];
	            System.out.println("country = " + country);
	            System.out.println("fatalities = " + fatalitiesPerCase);
	            if (country != null && !country.isEmpty()) {
	            	if (fatalitiesPerCase!= null && fatalitiesPerCase.length()>0) {
	            		System.out.println("countryNOTEMPTY = " + country);
	    	            System.out.println("fatalitiesNOTEMPTY = " + fatalitiesPerCase);
	            		fatalitiesPerCaseText.set(country);
	            		DoubleWritable converter = new DoubleWritable(0);
	            		converter.set(Double.parseDouble(fatalitiesPerCase));
		                context.write(fatalitiesPerCaseText, converter);
	            	}
	            	else {
		            	DoubleWritable converter = new DoubleWritable(0);
		            	System.out.println("fatalitiesEMPTY = " + Double.toString(converter.get()));
		            	context.write(fatalitiesPerCaseText, converter);
		            }
	            	
	            }
	        }*/
	    }
	}